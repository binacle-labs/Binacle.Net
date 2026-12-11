# frozen_string_literal: true

require 'cgi/escape'
require 'nokogiri'

module Binacle
  module SitesCore
    # The design's code block, the same on every site. A site gem includes it beside Markup.
    module CodeBlocks
      module_function

      # Wraps each code block that `selector` finds. The block, if given, runs on each one and may return the
      # head to use in place of the shared one. `plain` strips the highlighter's spans, leaving text.
      def name_code_blocks(fragment, selector:, plain: false)
        fragment.css(selector).each do |pre|
          code = pre.at_css('code')
          next unless code

          outer = pre.ancestors('div.highlighter-rouge').first || pre
          pre['class'] = 'code-block__pre'
          head = yield(pre, code, outer) if block_given?
          code.remove_attribute('class')
          drop_last_newline(code, plain)
          outer.replace(code_block(head || code_head_for(outer['data-name']), pre))
        end
      end

      def code_block(head, pre)
        <<~HTML.chomp
          <div class="code-block" data-code-block>
          #{head}
          #{pre.to_html}
          </div>
        HTML
      end

      # With no name there is no head, and the button floats in the corner.
      def code_head_for(name)
        return copy_button('copy-button code-block__copy') unless name

        code_head(code_label(name))
      end

      def code_label(name)
        %(<span class="label" data-code-lang>#{CGI.escapeHTML(name)}</span>)
      end

      def code_head(inner_html)
        %(<div class="code-block__head">#{inner_html}#{copy_button('copy-button')}</div>)
      end

      def copy_button(classes)
        %(<button type="button" class="#{classes}" data-copy hidden>Copy</button>)
      end

      # The newline that ends the code would show as an empty last line.
      def drop_last_newline(code, plain)
        if plain
          code.content = code.text.chomp
        else
          last = code.xpath('.//text()').last
          last.content = last.content.chomp if last
        end
      end
    end
  end
end
