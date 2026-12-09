# frozen_string_literal: true

require_relative 'markup'

module Binacle
  module SitesCore
    # The boxes that hold a section's words at the design's reading width.
    module Prose
      include Markup

      WORDS = %w[h1 h2 h3 h4 p ul ol].freeze
      ONE_LINE = 'prose--one-line'

      private

      # The heading and the words straight under it, then the rest.
      def open_body(blocks, split, one_line)
        opening = blocks.take_while { |block| words?(block) }
        [opening_html(opening, split, one_line), *beside(blocks.drop(opening.size), split)]
      end

      # A heading on its own keeps out of the box, for the space the design puts under it.
      def opening_html(blocks, split, one_line)
        return join(blocks) if blocks.size == 1 && split.empty?

        name_line(blocks) if one_line
        classes = []
        classes << ONE_LINE if one_line
        classes << 'split__text' if split.include?('split--text-right')
        prose(join(blocks), classes)
      end

      def name_line(blocks)
        blocks.each { |block| add_class(block, 'band__text') if block.name == 'p' }
      end

      # In a split all of it shares a box, or each block would take a cell of the grid.
      def beside(blocks, split)
        return runs(blocks) if split.empty? || blocks.size < 2

        [%(<div class="band__body">\n#{runs(blocks).join("\n")}\n</div>)]
      end

      # Every run of words sits in a prose box. The rest stands on its own.
      def runs(blocks)
        blocks.chunk_while { |one, next_one| words?(one) == words?(next_one) }.map do |run|
          words?(run.first) ? prose(join(run)) : join(run)
        end
      end

      # A block that brings its own prose is outside the run.
      def words?(block)
        WORDS.include?(block.name) && !block.classes.intersect?(%w[prose verdict])
      end

      def prose(html, classes = [])
        %(<div class="#{['prose', *classes].join(' ')}">\n#{html}\n</div>)
      end

      def join(blocks)
        blocks.map(&:to_html).join("\n")
      end
    end
  end
end
