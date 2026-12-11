# frozen_string_literal: true

require 'nokogiri'
require_relative 'frame'
require_relative 'markup'
require_relative 'prose'

module Binacle
  module SitesCore
    # Turns what kramdown writes into the design's sections. Every h1 and h2 starts one, and the attributes on
    # the heading say how the section looks. A site subclasses it and overrides the hooks at the bottom.
    class Sections
      include Markup
      include Prose
      include Frame

      HEADINGS = %w[h1 h2].freeze
      # What a heading may be marked on every site. Anything else is a typo, which would show as a section with
      # no look.
      BANDS = %w[
        band--compact band--deep band--mirrored band--numbered band--number-in-column band--number-in-row
        band--split band--tint band--wide
      ].freeze
      SPLITS = %w[split--centred split--text-left split--text-right].freeze
      BODIES = %w[band__body--code-left].freeze

      def initialize(html)
        @fragment = Nokogiri::HTML5.fragment(html)
      end

      def to_html
        prepare
        blocks = @fragment.element_children.to_a
        return @fragment.to_html if blocks.none? { |block| heading?(block) }

        groups(blocks).flat_map { |group| part(group) }.join("\n")
      end

      private

      # Hooks a site overrides.

      # Runs on the whole page before it is split.
      def prepare; end

      # The looks this site adds to the shared ones.
      def site_looks
        []
      end

      # A section whose look is the site's own. Gives back its html, or nil to build it the shared way.
      def site_section(_blocks, _looks, _label, _id)
        nil
      end

      # What a section is written as: the section and anything the site puts after it.
      def part(blocks)
        [section(blocks)]
      end

      # Cuts a section's blocks into those before the site's own part, that part, and those after it.
      def divide(blocks, _looks)
        [blocks, [], []]
      end

      def draw_columns(_columns)
        raise NotImplementedError, "#{self.class} divides a section but does not draw the part"
      end

      def heading?(block)
        HEADINGS.include?(block.name)
      end

      # Each heading with the blocks under it.
      def groups(blocks)
        unless heading?(blocks.first)
          raise ArgumentError, "a page starts with its heading, not: #{blocks.first.text.strip}"
        end

        blocks.slice_before { |block| heading?(block) }
      end

      def section(blocks)
        heading = blocks.first
        looks = known_looks(heading)
        label = heading.remove_attribute('data-label')
        id = heading.remove_attribute('id')
        heading.remove_attribute('class')
        site_section(blocks, looks, label, id) || shared_section(blocks, looks, label, id)
      end

      def shared_section(blocks, looks, label, id)
        name_heading(blocks.first, looks.intersect?(SPLITS))
        if label && looks.include?('band--mirrored')
          blocks = [label_over(blocks.first, label), *blocks]
          label = nil
        end

        inner, is_prose = body(blocks, looks)
        classes = body_classes(looks, is_prose)
        section_html(%(<div class="#{classes.join(' ')}">\n#{inner}\n</div>), looks & BANDS, label, id)
      end

      def body_classes(looks, is_prose)
        split = looks & SPLITS
        classes = ['band__body', *(looks & BODIES)]
        classes.push('split', *split) if split.any?
        classes << 'prose' if is_prose
        classes
      end

      def known_looks(heading)
        unknown = heading.classes.difference(BANDS, SPLITS, BODIES, [ONE_LINE], site_looks)
        return heading.classes if unknown.empty?

        raise ArgumentError, "no section look called #{unknown.join(', ')}, on: #{heading.text.strip}"
      end

      def name_heading(heading, split)
        if heading.name == 'h2'
          heading['class'] = 'band__heading'
        elsif split
          heading['class'] = 'split__title'
        end
      end

      # The inside of a section, and whether the whole of it is one prose box.
      def body(blocks, looks)
        before, own, after = divide(blocks, looks)
        refuse_rules([*before, *own, *after], blocks.first)
        return [join(before), true] if own.empty? && one_box?(before, looks)

        opened = open_body(before, looks & SPLITS, looks.include?(ONE_LINE))
        drawn = draw_columns(own) if own.any?
        [[*opened, *drawn, *runs(after)].join("\n"), false]
      end

      # A divide takes the rules it uses. One left over is a typo, which would draw a stray line.
      def refuse_rules(blocks, heading)
        return if blocks.none? { |block| block.name == 'hr' }

        raise ArgumentError, "a --- only ends columns, in: #{heading.text.strip}"
      end

      def one_box?(blocks, looks)
        !looks.intersect?([*SPLITS, ONE_LINE]) && blocks.all? { |block| words?(block) }
      end
    end
  end
end
